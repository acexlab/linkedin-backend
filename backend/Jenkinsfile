pipeline {
    agent any

    environment {
        IMAGE = "linkedin-api:${BUILD_NUMBER}"
        API_CONT = "linkedin-api"

        MYSQL_HOST = "linkedin-mysql"
        MYSQL_DB = "linkedin"
        MYSQL_USER = "root"
        MYSQL_PWD = "Madrollsbyme10$"

        NETWORK = "linkedin-net"
    }

    stages {

        stage('Checkout') {
            steps {
                checkout scm
            }
        }

        stage('Build Docker Image') {
            steps {
                bat 'docker build -t %IMAGE% .'
            }
        }

        stage('Stop Existing Container') {
            steps {
                bat 'docker rm -f %API_CONT%'
            }
        }

        stage('Run API Container') {
            steps {
                bat '''
                docker run -d ^
                  --name %API_CONT% ^
                  --network %NETWORK% ^
                  -p 5095:8080 ^
                  -e ConnectionStrings__DefaultConnection="server=%MYSQL_HOST%;port=3306;database=%MYSQL_DB%;user=%MYSQL_USER%;password=%MYSQL_PWD%;AllowPublicKeyRetrieval=true;SSL Mode=None" ^
                  -e Jwt__Secret="supersecretkey_mustbe32byteslong_pleasechangeinproduction!!" ^
                  -e Jwt__Issuer="LinkedIn" ^
                  -e Jwt__Audience="LinkedIn" ^
                  -e Jwt__AccessTokenMinutes=60 ^
                  -e Jwt__RefreshTokenDays=7 ^
                  -e Storage__LocalPath="uploads" ^
                  -e Storage__BaseUrl="/uploads" ^
                  %IMAGE%
                '''
            }
        }

        stage('Verify Container') {
            steps {
                bat 'docker ps'
            }
        }
    }
}