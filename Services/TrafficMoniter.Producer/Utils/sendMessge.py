from kafka import KafkaProducer
from pymongo import MongoClient
import os
import json
from dotenv import load_dotenv

def send_quans_to_kafka():
    load_dotenv()
    MONGO_URI = os.getenv("MONGO_URI")
    DB_NAME = os.getenv("MONGO_DB")
    COLLECTION_NAME = os.getenv("MONGO_COLLECTION")

    KAFKA_TOPIC = os.getenv("KAFKA_TOPIC")
    KAFKA_BOOTSTRAP = os.getenv("KAFKA_BOOTSTRAP_SERVERS")

    client = MongoClient(MONGO_URI)
    collection = client[DB_NAME][COLLECTION_NAME]

    producer = KafkaProducer(
        bootstrap_servers=KAFKA_BOOTSTRAP,
        value_serializer=lambda v: json.dumps(v).encode('utf-8')
    )

    count = 0
    for row in collection.find({}, {"maquan": 1, "tenquan": 1, "_id": 0}):
        try:
            print(f"Sending: {row}")
            producer.send(KAFKA_TOPIC, row)
            count += 1
        except Exception as e:
            print(f"Failed to send {row}: {e}")

    producer.flush()
   #  print(f"Đã gửi {count} message tới topic `{KAFKA_TOPIC}`")
    return count

# num_sent = send_quans_to_kafka()
# print(f"Tổng cộng đã gửi: {num_sent} messages")
