import grpc
import sendquans_pb2
import sendquans_pb2_grpc

# 🔑 Gửi access key đúng (giống như trong .env)
ACCESS_KEY = "anhkhoa_2405_producer"

def run():
    channel = grpc.insecure_channel("localhost:50051")
    stub = sendquans_pb2_grpc.QuanSenderStub(channel)

    try:
        response = stub.SendQuans(sendquans_pb2.SendRequest(access_key=ACCESS_KEY))
        print("✅ Server phản hồi:", response.message)
    except grpc.RpcError as e:
        print("❌ Lỗi:", e.code(), e.details())

if __name__ == "__main__":
    run()
