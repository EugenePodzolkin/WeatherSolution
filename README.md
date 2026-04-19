# WeatherSolution

Aplikácia pre meranie počasia založená na mikroslužbách, vytvorená pomocou .NET s využitím MongoDB a nasadená pomocou Dockeru a Kubernetes.

- WeatherWebAPI — main API service
- Weather.Processing — background worker (používa sa na aktualizáciu teploty dvakrát denne)
- MongoDB — primary database

## Run with Docker
```
docker-compose up --build
```

## Run with Kubernetes
```
kubectl apply -f k8s/
```

Access API (via port-forward):
```
kubectl port-forward svc/weather-api 8080:80
```

Swagger:
http://localhost:8080/swagger

  
