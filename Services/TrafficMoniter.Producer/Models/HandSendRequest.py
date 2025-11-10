from pydantic import BaseModel, Field
from typing import List, Optional


class FilterItem(BaseModel):
    maquan: str 

class Properties(BaseModel):
    receiver: str 
    filter: List[FilterItem]

class HandSendRequest(BaseModel):
    access_key: str 
    properties: Properties
