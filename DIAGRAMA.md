# 🗺️ Diagrama do Projeto — SpaceFarm API

## Diagrama de Classes

```
«abstract»
EquipamentoEspacial
─────────────────────────────────
+ Id: int
+ Nome: string
+ CodigoRegistro: string
+ DataLancamento: DateTime
+ Ativo: int
─────────────────────────────────
+ ObterDescricao(): string  «abstract»
+ CalcularIdadeEmDias(): int
+ Ativar() / Desativar()
        ▲                   ▲
        │ herança            │ herança
        │                   │
   Satelite           SensorRemoto
   ──────────────     ────────────────────
   TipoOrbita         TipoSensor
   AltitudeKm         LimiteMinimo
   Sensores []        LimiteMaximo
                      SateliteId
        │ 1..*
        ▼
   SensorRemoto


Fazenda  ──────1..*──────▶  LeituraSensor  ──────1..*──────▶  Alerta
──────────────────          ──────────────────                 ──────────────────
Nome                        FazendaId                          LeituraId
Proprietario                SensorId                           Mensagem
AreaHectares                Valor: double                      CriadoEm: DateTime
Localizacao                 Timestamp: DateTime                Resolvido: int
DataCadastro                GerouAlerta: int
```

---

## Fluxo de uma Leitura

```
Cliente HTTP
     │
     ▼
MonitoramentoController
POST /api/monitoramento/leitura
     │
     ▼
MonitoramentoService.RegistrarLeituraAsync()
     │
     ├─── Cria LeituraSensor (Timestamp = UtcNow)
     │
     ├─── Verifica se valor está fora do limite (SensorRemoto)
     │         ├── SIM → cria Alerta + MarcarComoAlerta()
     │         └── NÃO → salva leitura normalmente
     │
     ▼
LeituraRepository.AdicionarAsync()
     │
     ▼
Oracle Database (TB_LEITURA / TB_ALERTA)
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
