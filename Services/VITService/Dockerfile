FROM python:3.10-slim

# ====== ENV ======
ENV PYTHONDONTWRITEBYTECODE=1
ENV PYTHONUNBUFFERED=1
ENV PIP_NO_CACHE_DIR=1

WORKDIR /app

# ====== SYSTEM LIBS (opencv + torch) ======
RUN apt-get update && apt-get install -y --no-install-recommends \
    libglib2.0-0 \
    libgl1 \
    && rm -rf /var/lib/apt/lists/*

# ====== PYTHON DEPS ======
COPY app/requirements.txt /app/requirements.txt
RUN pip install --upgrade pip \
 && pip install --no-cache-dir -r /app/requirements.txt

# ====== APP CODE (COPY CÓ CHỌN LỌC) ======
COPY app/main.py /app/app/main.py
COPY app/services /app/app/services
COPY app/utils /app/app/utils
COPY app/model /app/app/model

EXPOSE 5004

CMD ["uvicorn", "app.main:app", "--host", "0.0.0.0", "--port", "5004"]
