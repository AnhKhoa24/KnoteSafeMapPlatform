from datetime import datetime
from pytz import timezone, utc

def parse_vn_time_to_utc(dt_str: str) -> datetime:
    hcm_tz = timezone("Asia/Ho_Chi_Minh")
    naive_dt = datetime.fromisoformat(dt_str)
    local_dt = hcm_tz.localize(naive_dt)
    return local_dt.astimezone(utc)
