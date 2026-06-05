# 🗺️ Diagrama do Projeto — SpaceFarm API

## Diagrama de Classes

```
                  «abstract»
                 SpaceEquipment
            ────────────────────────────
            Id: int
            Name: string
            RegisterCode: string
            LaunchDate: DateTime
            Active: bool
            GetDescription(): string 
            CalculateAgeInDays(): DateTime
            Activate(): void
            Deactivate(): void
              ▲                      ▲
     herança  │                      │  herança
              │        1..*          │
  Satellite         ────────▶   RemoteSensor
  ─────────────                  ────────────────────
  OrbitType: enum                SensorType: enum
  AltitudeKm: double             MinLimit: double
  Sensors: List<RemoteSensor>    MaxLimit: double
  AddSensor(sensor):void         SatelliteId: int
                                 IsOutOfBounds(double): bool
                                     │ 
                                     │  1..*
                                     │
              1..*                   ▼              1..*
Farm ─────────────────────▶   SensorReading ────────────────▶ Alert
──────────────────             ──────────────────              ──────────────────
Name: string                   FarmId: int                     ReadingId: int
Owner: string                  SensorId: int                   Message: string
AreaHectares: double           Value: double                   CreatedAt: DateTime
Location: string               Timestamp: DateTime             isResolved: int
RegistrationDate: DateTime     GeneratedAlert: int             Resolve(): void
                               TriggerAlert(): void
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
