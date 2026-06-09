# ProLink API End-to-End Test Script (Multi-Controller Version)

$BaseUrl = "http://localhost:5000"
$ApiUrl = "$BaseUrl/api"
$ContentType = "application/json"

Write-Host "==================================================" -ForegroundColor Cyan
Write-Host "         LinkedIn API Integration Tester" -ForegroundColor Cyan
Write-Host "==================================================" -ForegroundColor Cyan

# 1. Check if the server is running on port 5000
$portActive = Get-NetTCPConnection -LocalPort 5000 -ErrorAction SilentlyContinue
$startedServer = $false

if (-not $portActive) {
    Write-Host "[-] API server is not running on port 5000. Starting it in the background..." -ForegroundColor Yellow
    $serverProcess = Start-Process dotnet -ArgumentList "run --project backend.csproj --launch-profile http" -PassThru -NoNewWindow
    $startedServer = $true
    
    # Wait for the server to spin up
    Write-Host "Waiting for server to spin up on port 5000..." -ForegroundColor Yellow
    $timeout = 45
    $elapsed = 0
    while (-not (Get-NetTCPConnection -LocalPort 5000 -ErrorAction SilentlyContinue) -and $elapsed -lt $timeout) {
        Start-Sleep -Seconds 2
        $elapsed += 2
        Write-Host "Waiting... ($elapsed seconds)" -ForegroundColor Yellow
    }
    
    if (-not (Get-NetTCPConnection -LocalPort 5000 -ErrorAction SilentlyContinue)) {
        Write-Host "[-] Server failed to start on port 5000 within $timeout seconds." -ForegroundColor Red
        exit 1
    }
    Write-Host "[+] Server started successfully." -ForegroundColor Green
} else {
    Write-Host "[+] API server is already running on port 5000." -ForegroundColor Green
}

# Generate unique test user
$randomId = Get-Random -Minimum 1000 -Maximum 9999
$testEmail = "testuser_$randomId@linkedin.com"
$testUsername = "testuser_$randomId"
$testPassword = "Password123!"

$global:tests = @()

function Add-TestResult($name, $status, $details) {
    $global:tests += [PSCustomObject]@{
        Endpoint = $name
        Status   = $status
        Details  = $details
    }
}

# helper function to run requests
function Test-Endpoint($name, $method, $url, $headers = $null, $body = $null) {
    Write-Host "Testing $name..." -ForegroundColor Cyan
    try {
        $params = @{
            Uri = $url
            Method = $method
            TimeoutSec = 5
            ContentType = $ContentType
            UseBasicParsing = $true
        }
        if ($headers) { $params.Headers = $headers }
        if ($body) { $params.Body = $body }

        $res = Invoke-RestMethod @params
        if ($res.success) {
            Add-TestResult "$method $name" "PASSED" "Success response (Status 200/201)"
            Write-Host "[+] $name successful." -ForegroundColor Green
            return $res
        } else {
            Add-TestResult "$method $name" "FAILED" $res.message
            Write-Host "[-] $name failed: $($res.message)" -ForegroundColor Red
            return $null
        }
    } catch {
        $msg = $_.Exception.Message
        if ($_.Exception.Response) {
            try {
                $reader = New-Object System.IO.StreamReader($_.Exception.Response.GetResponseStream())
                $errRes = $reader.ReadToEnd() | ConvertFrom-Json
                if ($errRes.message) { $msg = $errRes.message }
            } catch {}
        }
        Add-TestResult "$method $name" "FAILED" $msg
        Write-Host "[-] $name failed: $msg" -ForegroundColor Red
        return $null
    }
}

# 2. Test Swagger Endpoint
Write-Host "`nTesting Swagger UI endpoint..." -ForegroundColor Cyan
try {
    $swaggerResponse = Invoke-WebRequest -Uri "$BaseUrl/index.html" -Method Get -TimeoutSec 5 -UseBasicParsing
    if ($swaggerResponse.StatusCode -eq 200) {
        Add-TestResult "GET / (Swagger UI)" "PASSED" "Loaded successfully (Status 200)"
        Write-Host "[+] Swagger UI loaded successfully." -ForegroundColor Green
    } else {
        Add-TestResult "GET / (Swagger UI)" "FAILED" "Status Code $($swaggerResponse.StatusCode)"
        Write-Host "[-] Swagger UI failed to load." -ForegroundColor Red
    }
} catch {
    Add-TestResult "GET / (Swagger UI)" "FAILED" $_.Exception.Message
    Write-Host "[-] Swagger UI failed: $($_.Exception.Message)" -ForegroundColor Red
}

# 3. Test Register
$regBody = @{
    email     = $testEmail
    password  = $testPassword
    userName  = $testUsername
    firstName = "Integration"
    lastName  = "Tester"
} | ConvertTo-Json
$regRes = Test-Endpoint "/auth/register" "POST" "$ApiUrl/auth/register" -body $regBody

# 4. Test Login
$loginBody = @{
    email    = $testEmail
    password = $testPassword
} | ConvertTo-Json
$loginRes = Test-Endpoint "/auth/login" "POST" "$ApiUrl/auth/login" -body $loginBody

$token = $null
if ($loginRes -and $loginRes.data) {
    $token = $loginRes.data.accessToken
}

# 5. Test Admin Login (SuperAdmin role endpoints verification)
$adminLoginBody = @{
    email    = "admin@linkedin.com"
    password = "Admin@123!"
} | ConvertTo-Json
$adminLoginRes = Test-Endpoint "/auth/login (Admin)" "POST" "$ApiUrl/auth/login" -body $adminLoginBody

$adminToken = $null
if ($adminLoginRes -and $adminLoginRes.data) {
    $adminToken = $adminLoginRes.data.accessToken
}

if ($token) {
    $headers = @{ Authorization = "Bearer $token" }

    # --- PROFILE ---
    # Update Profile
    $profileBody = @{
        firstName = "Integration"
        lastName  = "Tester"
        headline  = "Lead QA Automation Engineer"
        bio       = "Automating .NET Core 8 Web API endpoint tests."
        location  = "Seattle, WA"
    } | ConvertTo-Json
    $null = Test-Endpoint "/profile" "PUT" "$ApiUrl/profile" -headers $headers -body $profileBody

    # Get My Profile
    $null = Test-Endpoint "/profile/me" "GET" "$ApiUrl/profile/me" -headers $headers

    # --- POSTS ---
    # Create Post
    $postBody = @{
        content  = "Running automated tests across all controllers. #QA #API"
        postType = 0
        privacy  = 0
    } | ConvertTo-Json
    $postRes = Test-Endpoint "/posts" "POST" "$ApiUrl/posts" -headers $headers -body $postBody

    if ($postRes -and $postRes.data) {
        $postId = $postRes.data.id

        # React to Post
        $reactBody = @{ reactionType = 0 } | ConvertTo-Json
        $null = Test-Endpoint "/posts/{postId}/react" "POST" "$ApiUrl/posts/$postId/react" -headers $headers -body $reactBody

        # Comment on Post
        $commentBody = @{ content = "Great automation test coverage!" } | ConvertTo-Json
        $null = Test-Endpoint "/posts/{postId}/comment" "POST" "$ApiUrl/posts/$postId/comment" -headers $headers -body $commentBody
    }

    # Get Feed
    $null = Test-Endpoint "/posts/feed" "GET" "$ApiUrl/posts/feed" -headers $headers

    # --- NETWORK ---
    # Get Suggestions
    $null = Test-Endpoint "/network/suggestions" "GET" "$ApiUrl/network/suggestions" -headers $headers

    # Get Connections
    $null = Test-Endpoint "/network/connections" "GET" "$ApiUrl/network/connections" -headers $headers

    # --- MESSAGING ---
    # Get Conversations
    $null = Test-Endpoint "/messaging/conversations" "GET" "$ApiUrl/messaging/conversations" -headers $headers

    # --- JOBS ---
    # Search Jobs
    $null = Test-Endpoint "/jobs" "GET" "$ApiUrl/jobs?query=engineer" -headers $headers

    # --- COMPANIES ---
    # Search Companies
    $null = Test-Endpoint "/companies" "GET" "$ApiUrl/companies?query=Google" -headers $headers

    # --- SEARCH ---
    # Search All
    $null = Test-Endpoint "/search" "GET" "$ApiUrl/search?query=QA" -headers $headers

    # Search Suggestions
    $null = Test-Endpoint "/search/suggestions" "GET" "$ApiUrl/search/suggestions?query=Q" -headers $headers

    # --- NOTIFICATIONS ---
    # Unread Notifications Count
    $null = Test-Endpoint "/notifications/unread-count" "GET" "$ApiUrl/notifications/unread-count" -headers $headers

    # Get Notifications list
    $null = Test-Endpoint "/notifications" "GET" "$ApiUrl/notifications" -headers $headers
}

if ($adminToken) {
    $adminHeaders = @{ Authorization = "Bearer $adminToken" }

    # --- ADMIN CONTROLLER ---
    # Get Admin Dashboard
    $null = Test-Endpoint "/admin/dashboard" "GET" "$ApiUrl/admin/dashboard" -headers $adminHeaders

    # Get Managed Users List
    $null = Test-Endpoint "/admin/users" "GET" "$ApiUrl/admin/users" -headers $adminHeaders
}

# Shutdown server if we started it
if ($startedServer) {
    Write-Host "`nStopping background API server..." -ForegroundColor Yellow
    if ($serverProcess) {
        Stop-Process -Id $serverProcess.Id -Force -ErrorAction SilentlyContinue
    }
    Stop-Process -Name backend -Force -ErrorAction SilentlyContinue
}

# 8. Report Summary
Write-Host "`n==================================================" -ForegroundColor Cyan
Write-Host "                 SUMMARY REPORT" -ForegroundColor Cyan
Write-Host "==================================================" -ForegroundColor Cyan

$global:tests | Format-Table -AutoSize
