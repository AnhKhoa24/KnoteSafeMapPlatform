import grpc
from concurrent import futures
import os
from dotenv import load_dotenv

import sendquans_pb2
import sendquans_pb2_grpc
from sendMessge import send_quans_to_kafka

load_dotenv()
ACCESS_KEY = os.getenv("ACCESS_KEY")

class QuanSenderServicer(sendquans_pb2_grpc.QuanSenderServicer):
    def SendQuans(self, request, context):
        if request.access_key != ACCESS_KEY:
            context.set_code(grpc.StatusCode.UNAUTHENTICATED)
            context.set_details("Invalid access key.")
            return sendquans_pb2.SendResponse()

        count = send_quans_to_kafka()
        return sendquans_pb2.SendResponse(message=f"Đã gửi thành công {count} message tới Kafka topic.")

def serve():
    server = grpc.server(futures.ThreadPoolExecutor(max_workers=10))
    sendquans_pb2_grpc.add_QuanSenderServicer_to_server(QuanSenderServicer(), server)
    server.add_insecure_port("[::]:50051")
    print("🔌 gRPC server is running at port 50051")
    server.start()
    server.wait_for_termination()

if __name__ == "__main__":
    serve()
