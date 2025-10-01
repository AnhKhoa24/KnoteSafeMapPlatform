FROM python:3.11-slim

ENV PYTHONDONTWRITEBYTECODE=1 \
    PYTHONUNBUFFERED=1

WORKDIR /app

# Cài dependencies hệ thống
RUN apt-get update && apt-get install -y --no-install-recommends \
    build-essential gcc libglib2.0-0 libgl1 curl && \
    rm -rf /var/lib/apt/lists/*

# Cài torch bản CPU từ PyTorch index (nhanh & nhẹ hơn PyPI mặc định)
RUN pip install --no-cache-dir --upgrade pip && \
    pip install --no-cache-dir torch torchvision --index-url https://download.pytorch.org/whl/cpu

# Cài các lib còn lại
COPY requirements.txt .
RUN pip install --no-cache-dir -r requirements.txt && \
    rm -rf /root/.cache/pip

# Copy code và model
COPY App ./app
# COPY Models ./models

EXPOSE 5020

CMD ["uvicorn", "app.main:app", "--host", "0.0.0.0", "--port", "5020"]
