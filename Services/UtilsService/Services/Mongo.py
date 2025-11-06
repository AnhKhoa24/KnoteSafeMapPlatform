import os
from dotenv import load_dotenv
from typing import Optional, Dict, Any
from shapely.geometry import shape, Point
from motor.motor_asyncio import AsyncIOMotorClient

load_dotenv()
MONGO_URI = os.getenv("MONGO_URI")
DB_NAME = os.getenv("MONGO_DB")
COLLECTION_NAME = os.getenv("MONGO_COLLECTION")

client = AsyncIOMotorClient(MONGO_URI)
db = client[DB_NAME]
collection = db[COLLECTION_NAME]


async def create_point(lat: float, lng: float) -> Point:
    return Point(lng, lat)


async def is_point_in_district(point: Point, district_data: Dict[str, Any]) -> bool:
    geometry = district_data.get("geometry")
    if not geometry:
        return False
    try:
        polygon = shape(geometry)
        return polygon.contains(point)
    except Exception as e:
        print(f"[Error] Khi xử lý polygon: {e}")
        return False


async def find_district(point: Point) -> Optional[Dict[str, Any]]:
    async for feature in collection.find({}):
        if await is_point_in_district(point, feature):
            return {
                "maquan": feature.get("maquan"),
                "tenquan": feature.get("tenquan")
            }
    return None


# if __name__ == "__main__":
#     import asyncio

#     async def test():
#         test_lat = 10.806301
#         test_lng = 106.645434

#         point = await create_point(test_lat, test_lng)
#         result = await find_district(point)

#         if result:
#             print("Điểm nằm trong quận:")
#             print(f" → Mã quận: {result['maquan']}")
#             print(f" → Tên quận: {result['tenquan']}")
#         else:
#             print(" Không tìm thấy quận chứa điểm này.")

#     asyncio.run(test())
