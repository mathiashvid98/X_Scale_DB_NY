# PostgreSQL HA Search Engine - Setup Guide

## Overview
This project implements a search engine with PostgreSQL High Availability architecture:
- 1 Primary database (writes)
- 2 Read replicas (reads, load-balanced)
- SearchAPI (3 replicas) reading from replicas
- WebSearch Blazor UI
- Redis caching
- Prometheus & Grafana monitoring

## Prerequisites
- Docker Desktop
- Minikube
- Kubectl
- Helm 3
- .NET SDK 9.0
- PostgreSQL client (psql)

## Installation Steps

### 1. Install Required Tools

**macOS:**
```bash
brew install minikube kubectl helm
brew install --cask docker
brew install postgresql
```

**Windows:**
```powershell
choco install minikube kubernetes-cli kubernetes-helm docker-desktop postgresql
```

### 2. Start Minikube
```bash
minikube start --driver=docker
```

Enable NGINX Ingress:
```bash
minikube addons enable ingress
```

### 3. Install Bitnami PostgreSQL with HA
```bash
helm repo add bitnami https://charts.bitnami.com/bitnami
helm repo update
helm install postgresql bitnami/postgresql -f k8s/postgres-ha-values.yaml
```

Wait for PostgreSQL pods to be ready:
```bash
kubectl wait --for=condition=ready pod -l app.kubernetes.io/name=postgresql --timeout=120s
```

### 4. Build and Deploy Applications

Set Minikube's Docker environment:
```bash
eval $(minikube docker-env)
```

Build Docker images:
```bash
docker build -t searchapi:latest -f SearchAPI/Dockerfile .
docker build -t websearch:latest -f WebSearch/Dockerfile .
```

Deploy to Kubernetes:
```bash
kubectl apply -f k8s/00-postgres-secret.yaml
kubectl apply -f k8s/01-redis.yaml
kubectl apply -f k8s/02-searchapi.yaml
kubectl apply -f k8s/03-websearch.yaml
kubectl apply -f k8s/04-ingress.yaml
```

### 5. Deploy Monitoring (Optional)
```bash
kubectl apply -f k8s/05-prometheus-rbac.yaml
kubectl apply -f k8s/05-prometheus.yaml
kubectl apply -f k8s/06-grafana.yaml
```

### 6. Index Data into Database

Start port-forward to primary database (keep terminal open):
```bash
kubectl port-forward svc/postgresql-primary 5435:5432
```

In a new terminal, run the indexer:
```bash
export POSTGRES_CONNECTION_STRING="Server=localhost;Port=5435;User Id=mathiashvid;Password=1234;database=search"
dotnet run --project indexer
```

Choose option **2** for PostgreSQL when prompted.

### 7. Access the Application

Start Minikube tunnel (requires sudo, keep terminal open):
```bash
sudo minikube tunnel
```

Access the search engine:
- **WebSearch UI**: http://localhost/
- **SearchAPI**: http://localhost/api/search/{query}/{maxResults}
- **Grafana**: http://localhost:3000 (username: admin, password: admin)
- **Prometheus**: Port-forward with `kubectl port-forward svc/prometheus 9090:9090`

## Verify PostgreSQL Replication

Check that all databases have the same data:

```bash
# Port-forward to primary
kubectl port-forward postgresql-primary-0 5435:5432 &

# Port-forward to replica 1
kubectl port-forward postgresql-read-0 5436:5432 &

# Port-forward to replica 2
kubectl port-forward postgresql-read-1 5437:5432 &

# Query all three databases
PGPASSWORD=1234 psql -h localhost -p 5435 -U mathiashvid -d search -c "SELECT COUNT(*) FROM document;"
PGPASSWORD=1234 psql -h localhost -p 5436 -U mathiashvid -d search -c "SELECT COUNT(*) FROM document;"
PGPASSWORD=1234 psql -h localhost -p 5437 -U mathiashvid -d search -c "SELECT COUNT(*) FROM document;"
```

All three should return the same count (e.g., 3034 documents).

## Architecture Verification

Check that SearchAPI reads from replicas:
```bash
kubectl exec deployment/searchapi -- printenv | grep POSTGRES_CONNECTION_STRING
```

Should show: `Server=postgresql-read;Port=5432;User Id=mathiashvid;Password=1234;database=search`

View all pods:
```bash
kubectl get pods
```

Expected output:
- `postgresql-primary-0` (1/1 Running)
- `postgresql-read-0` (1/1 Running)
- `postgresql-read-1` (1/1 Running)
- `searchapi-*` (3 pods, 1/1 Running each)
- `websearch-*` (1/1 Running)
- `redis-*` (1/1 Running)

## Troubleshooting

### Localhost doesn't work
Make sure `sudo minikube tunnel` is running in a terminal and you've entered your password.

### WebSearch shows "Loading" forever
1. Check SearchAPI logs: `kubectl logs deployment/searchapi --tail=50`
2. Verify connection string in secret is correct
3. Restart SearchAPI: `kubectl rollout restart deployment/searchapi`

### No search results
Make sure you've indexed data using the indexer (Step 6).

### Port conflicts
If ports 5435, 5436, 5437 are in use, kill existing port-forwards:
```bash
pkill -f "port-forward"
```

### Reset everything
```bash
# Delete Minikube cluster
minikube delete

# Start fresh
minikube start --driver=docker
```

## Configuration

### Change Database Credentials
Edit `k8s/postgres-ha-values.yaml` and `k8s/00-postgres-secret.yaml`. 

For secrets, base64 encode your connection string:
```bash
echo -n "Server=postgresql-read;Port=5432;User Id=YOUR_USER;Password=YOUR_PASS;database=search" | base64
```

### Scale SearchAPI
```bash
kubectl scale deployment searchapi --replicas=5
```

### Scale PostgreSQL Replicas
Edit `k8s/postgres-ha-values.yaml` and change `read.replicaCount`, then:
```bash
helm upgrade postgresql bitnami/postgresql -f k8s/postgres-ha-values.yaml
```

## Assignment Requirements Met

✅ **PostgreSQL master-replica architecture** - 1 primary + 2 read replicas  
✅ **Automatic replication** - Handled by Bitnami PostgreSQL chart  
✅ **Writes to master** - Indexer connects to postgresql-primary  
✅ **Reads from replicas** - SearchAPI connects to postgresql-read (load-balanced)  
✅ **Kubernetes deployment** - All services running in Minikube  
✅ **High availability** - Multiple replicas for database and API  
✅ **Monitoring** - Prometheus & Grafana included  

## Support

For issues, check logs:
```bash
kubectl logs deployment/searchapi
kubectl logs deployment/websearch
kubectl logs postgresql-primary-0
kubectl logs postgresql-read-0
```
