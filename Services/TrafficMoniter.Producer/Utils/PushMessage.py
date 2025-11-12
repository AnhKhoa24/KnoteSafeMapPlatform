import os
import json
from Utils.MongoClient import get_collection
from Utils.KafkaClient import producer
import uuid

async def send_quans_to_kafka(properties):
    count = 0
    receiver_prop = properties.get("receiver", [])
    if isinstance(receiver_prop, list) and receiver_prop:
         receiver_prop = [r.get("user_id") for r in receiver_prop if "user_id" in r]
         
    print(">>========= [JOB START] ==========")

    collection = get_collection("Boundary_hcm")
    cursor = collection.find({})  

    async for row in cursor:
        maquan = row.get("maquan")
        tenquan = row.get("tenquan")

        message_data = {
            "id": str(uuid.uuid4()),
            "tenquan": tenquan,
            "maquan": maquan,
            "receiver": receiver_prop
        }

        key = str(uuid.uuid4()).encode("utf-8")
        
        producer.produce(
            os.getenv("KAFKA_TOPIC"),
            key = key,
            value=json.dumps(message_data).encode("utf-8")
        )
        count += 1

    producer.flush()
    print(f"[DONE] Sent {count} messages to Kafka.")
    print("========== [JOB END] ==========\n")

    return count
