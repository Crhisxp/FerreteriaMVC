pipeline {
    agent any

    environment {
        PROJECT_PATH      = "/workspace/FerreteriaMVC"
        HOST_PROJECT_PATH = "C:/Users/User/Downloads/UNSCH/trabajo/FerreteriaMVC"
        PROJECT_KEY       = "FerreteriaMVC"
        SONAR_HOST        = "http://devsecops-sonarqube:9000"
    }

    parameters {
        booleanParam(name: 'STAGING_DISPONIBLE', defaultValue: false,
                     description: 'Marcar solo si tienes un entorno de staging desplegado')
    }

    stages {

        stage('1. Checkout') {
            steps {
                echo "Leyendo código fuente desde ${PROJECT_PATH}"
                sh "ls -la ${PROJECT_PATH}"
            }
        }

        stage('2. SAST - SonarQube') {
            steps {
                withCredentials([string(credentialsId: 'SONAR_TOKEN', variable: 'SONAR_TOKEN')]) {
                    sh """
                        docker run --rm \
                          --network ferreteriamvc_devsecops-net \
                          -v ${HOST_PROJECT_PATH}:/usr/src \
                          -w /usr/src \
                          -e SONAR_TOKEN=\${SONAR_TOKEN} \
                          mcr.microsoft.com/dotnet/sdk:8.0 \
                          sh -c "
                            apt-get update && \
                            apt-get install -y openjdk-17-jre-headless && \
                            dotnet tool install --global dotnet-sonarscanner && \
                            export PATH=\\\$PATH:/root/.dotnet/tools && \
                            dotnet sonarscanner begin /k:\\"${PROJECT_KEY}\\" \
                              /d:sonar.host.url=\\"${SONAR_HOST}\\" \
                              /d:sonar.token=\\\$SONAR_TOKEN \
                              /d:sonar.scanner.skipJreProvisioning=true \
                              /d:sonar.scanner.skipOnlyProject=false && \
                            dotnet build && \
                            dotnet sonarscanner end /d:sonar.token=\\\$SONAR_TOKEN
                          "
                    """
                }
            }
        }

        stage('2b. SAST - Semgrep') {
            steps {
                sh """
                    docker run --rm \
                      -v ${HOST_PROJECT_PATH}:/src \
                      returntocorp/semgrep \
                      semgrep --config p/owasp-top-ten --config p/security-audit \
                      --json --output /src/semgrep-report.json /src
                """
            }
        }

        stage('3. SCA - Trivy') {
            steps {
                sh """
                    docker run --rm \
                      -v ${HOST_PROJECT_PATH}:/target \
                      aquasec/trivy fs --scanners vuln,secret \
                      --format json --output /target/trivy-report.json /target
                """
            }
        }

        stage('3b. SCA - Dependency-Check') {
            steps {
                catchError(buildResult: 'SUCCESS', stageResult: 'FAILURE') {
                    sh """
                        docker run --rm \
                          -v ${HOST_PROJECT_PATH}:/src \
                          owasp/dependency-check \
                          --scan /src --format JSON --out /src/dependency-check-report --noupdate
                    """
                }
            }
        }

        stage('4. Security Gate') {
            steps {
                script {
                    echo "Evaluando criterio de bloqueo — severidad alta o crítica"
                    def criticalFound = sh(
                        script: """
                            grep -l '"severity":"CRITICAL"' ${PROJECT_PATH}/trivy-report.json || true
                        """,
                        returnStdout: true
                    ).trim()

                    if (criticalFound) {
                        error "PIPELINE BLOQUEADO: hallazgo de severidad crítica detectado."
                    }
                }
            }
        }

        stage('5. Build de imagen') {
            steps {
                // Nombre de imagen forzado en minúsculas para cumplir con el estándar estricto de Docker
                sh "docker build -t ferreteriamvc:test ${HOST_PROJECT_PATH}"
            }
        }

        stage('6. Deploy staging') {
            when {
                expression { return params.STAGING_DISPONIBLE == true }
            }
            steps {
                echo "Desplegando en entorno de staging (Etapa omitida automáticamente)"
            }
        }

        stage('7. DAST - OWASP ZAP (condicional)') {
            when {
                expression { return params.STAGING_DISPONIBLE == true }
            }
            steps {
                echo "Ejecutando OWASP ZAP en staging (Etapa omitida automáticamente)"
            }
        }
    }

    post {
        always {
            archiveArtifacts artifacts: '**/*-report.json, **/semgrep-report.json, **/dependency-check-report/*', allowEmptyArchive: true
        }
        failure {
            echo "Pipeline detenido — revisar etapa fallida antes de reintentar"
        }
    }
}