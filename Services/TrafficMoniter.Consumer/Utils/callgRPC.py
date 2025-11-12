import grpc
import os
from dotenv import load_dotenv
from rGPC import notification_pb2
from rGPC import notification_pb2_grpc
load_dotenv()

RGPC_CHANNEL = os.getenv("RGPC_CHANNEL")

def send_notification(group_code: str, title: str, content: str):
    
    channel = grpc.insecure_channel(RGPC_CHANNEL)
    stub = notification_pb2_grpc.NotificationGrpcStub(channel)

    request = notification_pb2.NotificationRequest(
        groupCode=group_code,
        title=title,
        content=content
    )
    response = stub.SendNotification(request)
    print(response.message)
    return response
