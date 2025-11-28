FROM python:3.11-slim AS builder

WORKDIR /app

# Cài tool để build thư viện Python có C-extension
RUN apt-get update && apt-get install -y --no-install-recommends \
    gcc \
    libffi-dev \
    libssl-dev \
    && rm -rf /var/lib/apt/lists/*

COPY requirements.txt .

# Build wheels trước
RUN pip install --upgrade pip wheel \
 && pip wheel --wheel-dir=/wheels -r requirements.txt



# ============================
#       FINAL RUNTIME
# ============================
FROM python:3.11-slim

WORKDIR /app

# Cài runtime libs (nhẹ hơn dev libs)
RUN apt-get update && apt-get install -y --no-install-recommends \
    libssl3 \
    libffi8 \
    && rm -rf /var/lib/apt/lists/*

COPY --from=builder /wheels /wheels
RUN pip install --no-cache-dir /wheels/*

COPY . /app

ENV PYTHONUNBUFFERED=1

CMD ["python", "main.py"]
