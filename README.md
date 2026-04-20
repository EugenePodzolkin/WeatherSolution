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


### Pre bod:
```
  Pre ziskanie aktualnej teploty vyuzi API (WeatherAPI) dostupne na vzorovej fake URL:
GET https://nejakepocasie.net/{cityId}
```

je potrebné pridať
```
builder.Services.AddHttpClient<IWeatherApiClient, WeatherApiClient>(c =>
{
    c.BaseAddress = new Uri("https://nejakepocasie.net");
});
```
Musíte zmeniť volanie metódy GetFakeAsync na GetAsync.

IWeatherApiClient už má metódu GetAsync(int cityId)

aktuálne nastavené na metódu GetFakeAsync(int cityId), pre skontrolovanie funkčnosti projekta.



