pipeline {
    agent any
	triggers { pollSCM('H/2 * * * *') }
    stages{
        stage('Checkout') {steps {checkout scm}}
        stage('Restore') {steps {sh 'dotnet restore'}}
        stage('Build') {steps {sh 'dotnet build -c Release --no-restore'}}
        stage('Test') {
            steps {
                sh 'dotnet test -c Release --no-build --logger "junit;LogFilePath=TestResults/results.xml"'
            }
            post{
                always{
                    junit allowEmptyResults: true, testResults: '**/TestResults/*.xml'
                }
            }
        }
        stage('Publish') {steps {sh 'dotnet publish src/Demo.Api/DemoApp.Api.csproj -c Release -o out'}}
	}
    post{
        success {
            archiveArtifacts artifacts: 'out/**', fingerprint: true
        }
    }
}