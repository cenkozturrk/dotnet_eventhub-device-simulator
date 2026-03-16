# .NET Real-Time Streaming with Azure Event Hubs

This project shows a real time event streaming system built with .NET 10 and Azure Event Hubs.

The goal of this project is to show high-throughput event ingestion and streaming architectures commonly used in modern cloud systems.

---

## Architecture


IoT Device Simulator (.NET Producer)
           │
           ▼
Azure Event Hub (telemetry-stream)
           │
           ▼
Stream Processor (.NET Worker Service)
           │
           ▼
Logs / Monitoring

---

## Technologies Used

* .NET 10
* Azure Event Hubs
* Worker Services

