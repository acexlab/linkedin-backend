# Google Sign-In Setup Instructions

To enable Google Sign-In ("Continue with Google") in the ProLink LinkedIn clone, you need to configure an OAuth 2.0 Web Application in your Google Cloud Console and update the client ID in both the frontend and backend settings.

Follow the step-by-step instructions below:

---

## Step 1: Create OAuth Credentials on Google Cloud Console

1. **Open Google Cloud Console**:
   Go to [https://console.cloud.google.com/](https://console.cloud.google.com/) and sign in with your Google Account.

2. **Select or Create a Project**:
   * Click on the project dropdown at the top navigation bar.
   * Select an existing project or click **New Project** to create a new one (e.g., named `ProLink-SSO`).

3. **Configure OAuth Consent Screen**:
   * Navigate to the menu: **APIs & Services** > **OAuth consent screen**.
   * Choose **User Type**:
     * **External**: If you want anyone with a Google account to be able to sign in.
     * **Internal**: If your Google Workspace only allows accounts inside your domain.
   * Click **Create**.
   * Fill out the required **App information**:
     * **App name**: `ProLink`
     * **User support email**: Choose your email address.
     * **Developer contact information**: Enter your email address.
   * Click **Save and Continue**.
   * **Scopes**: Under scopes, add the following standard scopes:
     * `.../auth/userinfo.email` (View your email address)
     * `.../auth/userinfo.profile` (View your basic profile info)
     * `openid` (Associate you with your personal info on Google)
   * Click **Save and Continue**.
   * **Test Users**: Add your Google account email (and any other test accounts) so you can log in while the app is in the "Testing" state.
   * Click **Save and Continue** and complete the wizard.

4. **Create OAuth Client ID**:
   * Navigate to **APIs & Services** > **Credentials**.
   * Click **+ CREATE CREDENTIALS** at the top and select **OAuth client ID**.
   * Set **Application type** to **Web application**.
   * **Name**: `ProLink Web Client`
   * Under **Authorized JavaScript origins**, click **+ ADD URI** and enter:
     * `http://localhost:4200`
   * *Note: Since we use the Google Identity Services Javascript SDK (button rendering & direct callback flow), you do not need to configure "Authorized redirect URIs".*
   * Click **Create**.
   * A popup will show containing your **Client ID** (looks like `xxxxxxxxxx.apps.googleusercontent.com`) and **Client Secret**. Copy the **Client ID**.

---

## Step 2: Configure the Client ID in the Project

You must add your Google Client ID to both the frontend and backend code:

### 1. Update Frontend
1. Open the file [state.service.ts](file:///c:/Users/jonadh.ef/OneDrive%20-%20NeST%20Group/Documents/codes/Linkedin/frontend/src/app/services/state.service.ts).
2. Locate the property `GOOGLE_CLIENT_ID` (around line 563):
   ```typescript
   public readonly GOOGLE_CLIENT_ID = 'YOUR_GOOGLE_CLIENT_ID_GOES_HERE';
   ```
3. Replace `'YOUR_GOOGLE_CLIENT_ID_GOES_HERE'` with your copied Google Client ID:
   ```typescript
   public readonly GOOGLE_CLIENT_ID = '1234567890-example.apps.googleusercontent.com';
   ```

### 2. Update Backend
1. Open the file [appsettings.json](file:///c:/Users/jonadh.ef/OneDrive%20-%20NeST%20Group/Documents/codes/Linkedin/backend/appsettings.json).
2. Locate the `"Google"` block (around line 50):
   ```json
   "Google": {
     "ClientId": "YOUR_GOOGLE_CLIENT_ID_GOES_HERE"
   }
   ```
3. Replace `"YOUR_GOOGLE_CLIENT_ID_GOES_HERE"` with your Google Client ID:
   ```json
   "Google": {
     "ClientId": "1234567890-example.apps.googleusercontent.com"
   }
   ```

---

## Step 3: Run and Verify

1. **Start the Backend**:
   Run `dotnet run` (or launch in Visual Studio) from the `backend/` directory. It will start listening on `http://localhost:5000`.
   
2. **Start the Frontend**:
   Run `npm start` from the `frontend/` directory. It will compile and host on `http://localhost:4200`.

3. **Log In**:
   * Open `http://localhost:4200`.
   * The **Continue with Google** / **Sign in with Google** button will be rendered in the Hero section and in the Login and Signup modals.
   * Click the button to log in.
   * New users will be automatically registered in the system with their Google Name, Email, and Profile URL, and assigned the selected role (e.g. candidate or recruiter)!
