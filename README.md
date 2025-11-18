# 📦 PedidosApp  
Sistema completo composto por:

- **API .NET 10 (Web API)**
- **Autenticação JWT**
- **Persistência via JSON**
- **WPF (.NET Framework 4.6)**
- **Padrão MVVM**
- **Testes de Integração (xUnit)**
- **Code Coverage (Coverlet + ReportGenerator)**
- **CI via GitHub Actions**

## 🏗️ Arquitetura Geral
```
PedidosApp/
    ApiPedidos/
    ApiPedidos.Tests/
    WpfPedidos/
    coverage-report/
    README.md
```

## 🔐 Autenticação (JWT)
Senha final = SenhaBase + DataAtual(yyyyMMdd)

## 🚀 Executando a API
```
dotnet run
```

## 🧪 Executando os Testes
```
dotnet test
```

## 📊 Coverage
```
dotnet test --collect:"XPlat Code Coverage"
reportgenerator -reports:"ApiPedidos.Tests/TestResults/*/coverage.cobertura.xml" -targetdir:"coverage-report" -reporttypes:"Html;Badges"
```

## 🖥️ Aplicação WPF (MVVM)
Consumirá os endpoints protegidos por JWT.

## 📁 Persistência JSON
Arquivos em:
```
ApiPedidos/Data/
```

## 👷‍♂️ Boas Práticas
✔ Repository  
✔ JWT  
✔ Locks  
✔ Integration Tests  
✔ CI ready  
✔ MVVM