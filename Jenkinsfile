pipeline {
  agent any
  triggers { pollSCM('H/2 * * * *') }
  tools { nodejs 'node22' }  
  stages {
    stage('Build & Test') {
      parallel {
        stage('Backend .NET') {
          stages {
            stage('Restore') { steps { sh 'dotnet restore' } }
            stage('Build')   { steps { sh 'dotnet build -c Release --no-restore' } }
            stage('Test')    { steps { sh "dotnet test -c Release --no-build --logger 'junit;LogFilePath=${WORKSPACE}/TestResults/results.xml'" } }
            stage('Publish') { steps { sh 'dotnet publish src/Demo.Api/DemoApp.Api.csproj -c Release -o out' } }
          }
        }
        stage('Frontend React') {
          steps {
            dir('app') {
              sh 'npm ci'
              sh 'npm run build'
            }
          }
        }
      }
    }
    stage('Deploy') {
      steps {
        sh 'docker compose -p demoapp up -d --build'
      }
    }
  }
  post {
    success { archiveArtifacts artifacts: 'out/**, app/dist/**', fingerprint: true }
    always  { junit allowEmptyResults: true, testResults: 'TestResults/*.xml' }
  }
}