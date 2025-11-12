import os
import time
import json
from kafka import KafkaConsumer, errors
from dotenv import load_dotenv
load_dotenv()

MAX_RETRIES = int(os.getenv("MAX_RETRIES", 10))
RETRY_DELAY = int(os.getenv("RETRY_DELAY", 5))

def connect_kafka_consumer():
    TOPIC = os.getenv("TOPIC")
    SERVER_KAFKA = os.getenv("SERVER_KAFKA")
    GROUP_ID = os.getenv("GROUP_ID")

    print(f"[CONNECTING] SERVER_KAFKA: {SERVER_KAFKA}")
    print(f"[CONNECTING] TOPIC: {TOPIC}")
    print(f"[CONNECTING] GROUP_ID: {GROUP_ID}")

    consumer = None

    for i in range(MAX_RETRIES):
        try:
            consumer = KafkaConsumer(
                bootstrap_servers=SERVER_KAFKA.split(","), 
                group_id=GROUP_ID,
                value_deserializer=lambda m: json.loads(m.decode("utf-8")),
                auto_offset_reset='earliest',
                enable_auto_commit=False,
                session_timeout_ms=45000, 
            )
            consumer.subscribe([TOPIC])
            print("[SUCCESS] Kafka connected.")
            break

        except errors.NoBrokersAvailable:
            print(f"[RETRY] Kafka not ready. Attempt {i+1}/{MAX_RETRIES}")
            time.sleep(RETRY_DELAY)

        except Exception as ex:
            print(f"[ERROR] Unexpected Kafka error: {ex}")
            time.sleep(RETRY_DELAY)

    if not consumer:
        raise RuntimeError("[FATAL] Can't connect to Kafka after retries.")

    time.sleep(2)
    print("Subscribed topics:", consumer.subscription())
    print("Partitions:", consumer.assignment())

    return consumer
