from pydantic import BaseModel, Field

class SchedulerControlRequest(BaseModel):
    command: str = Field(
        ...,
        title="Scheduler command",
        description="Chọn 1 trong các giá trị: ON, OFF, RELOAD",
        example="RELOAD"
    )
    adminkey: str = Field(
        ...,
        title="Admin Key",
        description="Key bí mật để điều khiển scheduler",
        example="123456"
    )
