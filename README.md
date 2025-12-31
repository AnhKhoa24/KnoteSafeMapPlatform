# SafeMap Platform – Microservice-based Rescue Map System

## Overview

SafeMap Platform là một hệ thống bản đồ cứu hộ được xây dựng theo kiến trúc **Microservices**, nhằm hỗ trợ:

- Theo dõi vị trí người dùng và lực lượng cứu hộ theo thời gian thực
- Điều phối cứu hộ dựa trên khoảng cách địa lý
- Thống kê, phân tích và trực quan hóa dữ liệu cứu hộ trên bản đồ

Hệ thống được thiết kế hướng tới **khả năng mở rộng**, **độ trễ thấp**, và **tách biệt rõ ràng trách nhiệm giữa các service**.

---

## System Architecture

![System Architecture](docs/images/system-architecture.png)

Hệ thống bao gồm nhiều service độc lập, giao tiếp với nhau thông qua HTTP và Message-based communication.

### Architecture Highlights

- Microservices Architecture
- Database per Service
- Event-driven (publish/subscribe)
- Scalable & fault-tolerant design

---

## Core Services

### 1. API Gateway

- Entry point cho toàn bộ client (Web / Mobile)
- Xác thực và phân quyền bằng JWT
- Routing request đến các backend services

### 2. Identity Service

- Quản lý người dùng, vai trò (victim, rescuer, admin)
- Authentication & Authorization
- Refresh Token & Role-based Access Control

### 3. Map & Location Service

- Lưu trữ và xử lý dữ liệu vị trí (latitude, longitude)
- Tìm kiếm cứu hộ gần nhất bằng thuật toán Haversine
- Phân trang và lọc theo trạng thái online

### 4. Rescue Management Service

- Quản lý vòng đời cứu hộ:
  - Created
  - In-progress
  - Completed
  - Cancelled
- Đảm bảo tính toàn vẹn giao dịch (atomic transaction)

### 5. Notification Service

- Gửi thông báo thời gian thực
- Push notification cho thiết bị di động
- Hỗ trợ background notification

### 6. Analytics & Statistics Service

- Thống kê:
  - Số ca cứu hộ thành công
  - Ca bị hủy
  - Ca đang xử lý
- Chuẩn bị dữ liệu cho biểu đồ và heatmap

---

## Technology Stack

### Backend

- :contentReference[oaicite:0]{index=0}
- RESTful APIs
- Entity Framework Core
- Clean Architecture & DDD
- CQRS pattern

### Database

- :contentReference[oaicite:1]{index=1}
- Database-per-service
- Transaction & consistency handling

### Realtime & Messaging

- :contentReference[oaicite:2]{index=2}
- Event-based communication

### Infrastructure

- :contentReference[oaicite:3]{index=3}
- Docker Compose (development)
- Designed for Kubernetes deployment

### Frontend & Client

- Web & Mobile clients
- Map visualization (WebGIS-based)

---

## Key Features

- Real-time rescue tracking on map
- Nearest rescuer detection
- Low-latency rescue coordination
- Statistical dashboards
- Heatmap of rescue hotspots
- Secure authentication with JWT & Refresh Token

---

## Data Flow (Rescue Scenario)

1. Victim gửi yêu cầu cứu hộ
2. Map Service xác định vị trí
3. Rescue Service tìm rescuer phù hợp
4. Notification Service gửi thông báo
5. Realtime update hiển thị trên bản đồ
6. Kết quả được ghi nhận cho thống kê

---

## Screenshots

::contentReference[oaicite:4]{index=4}

> 📌 *Replace images in `docs/images/` with actual screenshots of your system.*

---

## Getting Started

### Prerequisites

- Docker & Docker Compose
- .NET 8 SDK
- SQL Server

### Run with Docker Compose

```bash
docker compose up -d --build
```
