import json
import os
import time
from kafka import KafkaConsumer,errors
from dotenv import load_dotenv
from Utils.db_utils import get_cams_by_maquan
from Utils.image_utils import download_image_to_memory
from Utils.prediction_utils import predict_multiple_images

load_dotenv()

TOPIC = os.getenv("TOPIC")
SERVER_KAFKA = os.getenv("SERVER_KAFKA")
GROUP_ID = os.getenv("GROUP_ID")
DOMAIN = os.getenv("DOMAIN")

print(f"[CONNECTING] SERVER_KAFKA: {SERVER_KAFKA} ...")
print(f"[CONNECTING] TOPIC: {TOPIC} ...")
print(f"[CONNECTING] GROUP_ID: {GROUP_ID} ...")

# ===========================
# Retry kết nối Kafka
# ===========================
MAX_RETRIES = 10
RETRY_DELAY = 5  
consumer = None
for i in range(MAX_RETRIES):
    try:
        consumer = KafkaConsumer(
            bootstrap_servers=[SERVER_KAFKA],
            group_id=GROUP_ID,
            value_deserializer=lambda m: json.loads(m.decode("utf-8")),
            auto_offset_reset='earliest',
            enable_auto_commit=True,
        )
        consumer.subscribe([TOPIC])
        print("[SUCCESS] Kafka connected.")
        break
    except errors.NoBrokersAvailable:
        print(f"[TRYING] Kafka not available yet. Retry {i+1}/{MAX_RETRIES}...")
        time.sleep(RETRY_DELAY)
    except Exception as ex:
        print(f"[ERROR] Unexpected Kafka connection error: {ex}")
        time.sleep(RETRY_DELAY)

if not consumer:
    raise RuntimeError("[ERROR] Failed to connect to Kafka after retries.")

# ===========================
# Consumer Logic
# ===========================

time.sleep(2)
print("Subscribe topic:", consumer.subscription())
print("Partition assigned:", consumer.assignment())
print("🟢 Listening to Kafka...")

####======Logic==========
try:
    for msg in consumer:
        data = msg.value
        maquan = data.get("maquan")
        tenquan = data.get("tenquan")

        print(f"\nA new message: {tenquan} ({maquan})")

        cams = get_cams_by_maquan(maquan)
        print(f"Have {len(cams)} cameras in {tenquan}")

        images = []
        filenames = []

        for cam in cams:
            cam_id = cam.get("camId")
            url = cam.get("url", {}).get("HCMC")
            if not url:
                continue

            full_url = f"{DOMAIN}{url}"
            image_data = download_image_to_memory(full_url)

            if image_data:
                images.append(image_data)
                filenames.append(f"{cam_id}.jpg")

        if images:
            print(f"Predicting {len(images)} photos...")
            # result = predict_multiple_images(images, filenames)
            result = predict_multiple_images(images, filenames, cams)

            print("Prediction result:", result)
        else:
            print("No photos predicted success.")

except Exception as e:
    print(f"Consumer Errors: {e}")
