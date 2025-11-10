from confluent_kafka import Producer
import os
from dotenv import load_dotenv

load_dotenv()

kafka_config = {
    "bootstrap.servers": os.getenv("KAFKA_BOOTSTRAP_SERVERS"),
    "socket.keepalive.enable": True,
    "message.send.max.retries": 5,
    "retry.backoff.ms": 500,
    "enable.idempotence": False,
}

producer = Producer(kafka_config)
print("[INIT] Kafka Producer is ready.")
