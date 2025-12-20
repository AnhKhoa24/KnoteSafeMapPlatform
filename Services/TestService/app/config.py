import os
from dotenv import load_dotenv
load_dotenv()

AUTH_REGISTER_URL = os.getenv("AUTH_REGISTER_URL")
JOINMAP = os.getenv("JOINMAP")
UPDATESTATUS = os.getenv("UPDATESTATUS")
GETDEMOUSER = os.getenv("GETDEMOUSER")

CONCURRENCY = int(os.getenv("CONCURRENCY", "20"))
REQUEST_TIMEOUT = int(os.getenv("REQUEST_TIMEOUT", "10"))
