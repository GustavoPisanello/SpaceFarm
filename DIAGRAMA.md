# 🗺️ Diagrama do Projeto — SpaceFarm API

## Diagrama de Classes

```
                        «abstract»
                       SpaceEquipment
                  ────────────────────────────
                  Id, Name, RegisterCode
                  LaunchDate, Active: int
                  GetDescription() «abstract»
                  CalculateAgeInDays()
                  Activate() / Deactivate()
                       ▲               ▲
              herança  │               │  herança
                       │               │
                  Satellite        RemoteSensor
                  ─────────────    ────────────────────
                  OrbitType        SensorType
                  AltitudeKm       MinLimit, MaxLimit
                  Sensors []       SatelliteId
                  AddSensor()      IsOutOfBounds(double)
                       │ 1..*              │ 1..*
                       ▼                  ▼
Farm ────────1..*────▶ SensorReading ────────1..*────▶ Alert
──────────────────     ──────────────────              ──────────────────
Name                   FarmId: int                     ReadingId: int
Owner                  SensorId: int                   Message: string
AreaHectares           Value: double                   CreatedAt: DateTime
Location               Timestamp: DateTime             Resolved: int
RegistrationDate       GeneratedAlert: int
```

---

## Fluxo de uma Leitura

```
Cliente HTTP
     │
     ▼
MonitoringController
POST /api/monitoring/reading
     │
     ▼
MonitorService.RegisterReadingAsync()
     │
     ├── Valida FarmId e SensorId
     │
     ├── Cria SensorReading (Timestamp = UtcNow)
     │
     ├── Salva leitura no banco (gera Id)
     │
     ├── Verifica IsOutOfBounds(value)
     │         ├── SIM → cria Alert + MarkAsAlert()
     │         └── NÃO → encerra normalmente
     │
     ▼
Oracle Database (TB_READING / TB_ALERT)
```

---

## Arquitetura em Camadas

```
┌─────────────────────────────────────────┐
│              Controllers                │  ← recebe HTTP, valida entrada
├─────────────────────────────────────────┤
│          Application / Services         │  ← regras de negócio
├─────────────────────────────────────────┤
│         Domain (Entities + Interfaces)  │  ← modelos e contratos
├─────────────────────────────────────────┤
│    Infrastructure (Repositories + DB)   │  ← acesso ao Oracle via EF Core
└─────────────────────────────────────────┘
```

---

## Relações entre Entidades

| Relação | Tipo | Descrição |
|---|---|---|
| SpaceEquipment → Satellite | Herança | Satellite herda os campos base |
| SpaceEquipment → RemoteSensor | Herança | RemoteSensor herda os campos base |
| Satellite → RemoteSensor | 1 para N | Um satélite tem vários sensores |
| Farm → SensorReading | 1 para N | Uma fazenda tem várias leituras |
| RemoteSensor → SensorReading | 1 para N | Um sensor gera várias leituras |
| SensorReading → Alert | 1 para N | Uma leitura pode gerar vários alertas |
