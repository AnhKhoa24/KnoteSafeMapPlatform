import aiohttp
import asyncio
import os
from dotenv import load_dotenv
load_dotenv()
SENDNOTIFICATION_API = os.getenv("SENDNOTIFICATION_API")

async def send_broadcast(group: str, members: list[str], title: str, content: str):
    url = SENDNOTIFICATION_API
    payload = {
        "groupCodes": [
            {
                "group": group,
                "members": members
            }
        ],
        "title": title,
        "content": content
    }
    headers = {"Content-Type": "application/json"}

    try:
        async with aiohttp.ClientSession() as session:
            async with session.post(url, json=payload, headers=headers, timeout=aiohttp.ClientTimeout(total=10)) as resp:
                result = await resp.text()
                print(f"[Status] {resp.status}")
                print(f"[Response] {result}")
                return result
    except aiohttp.ClientError as e:
        print(f"[Error] Network error: {e}")
    except asyncio.TimeoutError:
        print("[Error] Request timed out")


def generate_traffic_message(docs: list):
    if not docs:
        return None

    quan = docs[0].get("tenquan", "Thành phố Hồ Chí Minh")
    desc_list = [doc.get("desc") for doc in docs if doc.get("desc")]
    unique_desc = list(set(desc_list)) 

    if len(unique_desc) == 1:
        desc_str = unique_desc[0]
        msg = f"Tình trạng ùn tắc giao thông đã xảy ra trên đoạn đường {desc_str} tại {quan}. Vui lòng di chuyển cẩn thận hoặc cân nhắc lộ trình khác."
    else:
        desc_str = ", ".join(unique_desc[:-1]) + f" và {unique_desc[-1]}"
        msg = f"Tình trạng ùn tắc giao thông đã xảy ra trên các đoạn đường {desc_str} tại {quan}. Vui lòng di chuyển cẩn thận hoặc cân nhắc lộ trình khác."
    return msg
