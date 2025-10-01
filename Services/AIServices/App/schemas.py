from pydantic import BaseModel, Field
from typing import List, Dict

class BBox(BaseModel):
    class_name: str
    confidence: float
    xmin: int
    ymin: int
    xmax: int
    ymax: int

class DetectResponse(BaseModel):
    detections: List[BBox]
    counts: Dict[str, int]
    device: str
    inference_ms: float
