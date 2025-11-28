import asyncio
from Utils.image_utils import download_image_byId, GetImgURL
from Utils.kafka_connection import connect_kafka_consumer
from Utils.db_utils import get_cams_by_maquan, save_predictions
from Utils.prediction_utils import predict_mutiple_batch
from Utils.SendNotification import generate_traffic_message, send_broadcast
from Utils.log import LogHeaderMSG

async def main():
    consumer = await connect_kafka_consumer()
    print("🟢 Listening to Kafka...")
    getPrefixURL = await GetImgURL()

    try:
       async for msg in consumer:
         data = msg.value
         id = data.get("id")
         maquan = data.get("maquan")
         receiver = data.get("receiver", [])
         LogHeaderMSG(id, msg)

         cams = await get_cams_by_maquan(maquan)
         
         # Lấy ảnh
         images_filenames = [
            (await download_image_byId(cam["camId"], getPrefixURL), f"{cam['camId']}.jpg")
            for cam in cams
            if cam.get("camId")
         ]

         # Lọc ảnh khả dụng
         images_filenames = [(img, fname) for img, fname in images_filenames if img]

         if images_filenames:
            images, filenames = zip(*images_filenames)
            print(f"Predicting {len(images)} photos...")

            # Dự đoán các ảnh và lưu vào MongoDB
            result = await predict_mutiple_batch(images, filenames)
            print("Prediction result:", result)
            
            if result is not None:
               saveRecord = await save_predictions(result, cams)

               #Phát thông báo
               if saveRecord is not None:
                  msg_content = generate_traffic_message(saveRecord)
                  msg_title = f"Thông báo tình trạng giao thông!"
                  await send_broadcast(maquan, receiver, msg_title, msg_content)
               
            
         await consumer.commit()
    except Exception as e:
        print(f"Consumer Errors: {e}")
    finally:
        await consumer.stop()
        print("Kafka consumer stopped.")

asyncio.run(main())
