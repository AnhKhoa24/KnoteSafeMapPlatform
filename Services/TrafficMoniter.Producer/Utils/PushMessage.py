import os
import json
from Utils.MongoClient import get_collection
from Utils.KafkaClient import producer

async def send_quans_to_kafka(properties):
    count = 0
    filter_list = properties.get("filter", [])
    receiver = properties.get("receiver")

    print("========== [JOB START] ==========")
    print("[INFO] Receiver:", receiver)
    print("[INFO] Filter:", filter_list)

    collection = get_collection("Boundary_hcm")

    query = {}
    if filter_list:
        maquans = [item["maquan"] for item in filter_list if "maquan" in item]
        query = {"maquan": {"$in": maquans}}

    print("[DEBUG] MongoDB query:", query)

    async for row in collection.find(query, {"maquan": 1, "tenquan": 1, "_id": 0}):
        message_data = {
            **row,
            "properties": properties 
        }
        print(f"[KAFKA] Sending message: {message_data}")
        producer.produce(
            os.getenv("KAFKA_TOPIC"),
            value=json.dumps(message_data).encode("utf-8")
        )
        count += 1

    producer.flush()
    print(f"[DONE] Sent {count} messages to Kafka.")
    print("========== [JOB END] ==========\n")
    return count
