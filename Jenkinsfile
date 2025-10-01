pipeline {
  agent any

  environment {
    REGISTRY = "docker.io/khoadevsayhehe"   // đổi tên DockerHub của bạn
    IMAGE    = "${REGISTRY}/gateway"
    GIT_CRED = "github-cred"        // ID credentials GitHub trong Jenkins
    DOCKER_CRED = "dockerhub-cred"  // ID credentials DockerHub trong Jenkins
    KUBECONFIG_CRED = "kubeconfig"  // ID kubeconfig trong Jenkins
  }

  stages {
    stage('Checkout') {
      steps {
        checkout scm
      }
    }

    stage('Build & Push Docker Image') {
      steps {
        withCredentials([usernamePassword(credentialsId: "${DOCKER_CRED}", passwordVariable: 'DOCKER_PASS', usernameVariable: 'DOCKER_USER')]) {
          sh """
            echo "${DOCKER_PASS}" | docker login -u "${DOCKER_USER}" --password-stdin
            docker build -t ${IMAGE}:${BUILD_NUMBER} Gateway
            docker push ${IMAGE}:${BUILD_NUMBER}
          """
        }
      }
    }

    stage('Deploy to K8s') {
      steps {
        withCredentials([file(credentialsId: "${KUBECONFIG_CRED}", variable: 'KUBECONFIG')]) {
          sh """
            kubectl --kubeconfig=$KUBECONFIG set image deployment/gateway gateway=${IMAGE}:${BUILD_NUMBER} -n default || \
            kubectl --kubeconfig=$KUBECONFIG apply -f K8S/gateway-deployment.yaml
          """
        }
      }
    }
  }

  post {
    success {
      echo "Gateway deployed thành công với image tag ${BUILD_NUMBER}"
    }
    failure {
      echo "Build/Deploy Gateway thất bại"
    }
  }
}
