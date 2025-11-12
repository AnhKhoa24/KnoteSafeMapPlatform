from pydantic import BaseModel, Field
from typing import List, Optional


class FilterItem(BaseModel):
    user_id: str 

class Properties(BaseModel):
    type: str 
    receiver: List[FilterItem]

class HandSendRequest(BaseModel):
    access_key: str 
    properties: Properties
