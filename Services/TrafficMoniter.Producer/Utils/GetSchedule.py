from bson import ObjectId
from Utils.MongoClient import get_collection

async def GetSchedule():
    schedules = get_collection("Schedule")
    cursor = schedules.find({"enabled": True})
    results = []
    async for doc in cursor:
        doc["_id"] = str(doc["_id"])
        results.append(doc)
    return results
