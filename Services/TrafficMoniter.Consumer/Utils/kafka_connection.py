import os
import asyncio
import json
from aiokafka import AIOKafkaConsumer
from dotenv import load_dotenv

load_dotenv()

MAX_RETRIES = int(os.getenv("MAX_RETRIES", 10))
RETRY_DELAY = int(os.getenv("RETRY_DELAY", 5))

async def connect_kafka_consumer():
    TOPIC = os.getenv("TOPIC")
    SERVER_KAFKA = os.getenv("SERVER_KAFKA")
    GROUP_ID = os.getenv("GROUP_ID")

    print(f"[CONNECTING] SERVER_KAFKA: {SERVER_KAFKA}")
    print(f"[CONNECTING] TOPIC: {TOPIC}")
    print(f"[CONNECTING] GROUP_ID: {GROUP_ID}")

    consumer = None

    for i in range(MAX_RETRIES):
        try:
            consumer = AIOKafkaConsumer(
                TOPIC,
                bootstrap_servers=SERVER_KAFKA.split(","),
                group_id=GROUP_ID,
                value_deserializer=lambda m: json.loads(m.decode("utf-8")),
                auto_offset_reset='earliest',
                enable_auto_commit=False,
                session_timeout_ms=45000,
            )
            await consumer.start()
            print("[SUCCESS] Kafka connected.")
            break

        except Exception as ex:
            print(f"[RETRY] Kafka connection failed. Attempt {i+1}/{MAX_RETRIES}, error: {ex}")
            await asyncio.sleep(RETRY_DELAY)

    if not consumer:
        raise RuntimeError("[FATAL] Can't connect to Kafka after retries.")

    print("Subscribed topics:", consumer.subscription())
    print("Partitions:", consumer.assignment())

    return consumer
