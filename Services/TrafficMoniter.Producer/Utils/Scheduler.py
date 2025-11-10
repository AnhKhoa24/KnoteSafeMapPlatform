# from Utils.sendMessge import send_quans_to_kafka

# def scheduled_job():
#     try:
#         count = send_quans_to_kafka()
#         print(f"[SUCCESS] Successfully sent {count} messages to Kafka.")
#     except Exception as e:
#         print(f"[ERROR] Error sending message: {e}")

# def setup_scheduler(scheduler, minutes: int):
#     scheduler.remove_all_jobs()
#     scheduler.add_job(scheduled_job, "interval", minutes=minutes)
#     print(f"[ON] Scheduler resets every {minutes} minutes.")



from apscheduler.triggers.interval import IntervalTrigger
from apscheduler.triggers.cron import CronTrigger
from apscheduler.triggers.date import DateTrigger
from bson import ObjectId
from Utils.TimeHelper import parse_vn_time_to_utc
from Utils.GetSchedule import GetSchedule
from Utils.PushMessage import send_quans_to_kafka 
import os

async def load_jobs_from_db(scheduler):
    schedule_list = await GetSchedule() 

    for job in schedule_list:
        job_id = job["_id"]
        job_type = job.get("type")
        job_name = job.get("job_name")
        job_kwargs = { "properties": job.get("properties", {}) }

        try:
            if job_type == "interval":
                defaultTime = int(os.getenv("DEFAULT_TIME"))
                minutes = job.get("interval_minutes", defaultTime)
                trigger = IntervalTrigger(minutes=minutes)

            elif job_type == "cron":
                cron = job["cron"]
                trigger = CronTrigger(
                    hour=cron.get("time", 0),
                    minute=cron.get("minute", 0),
                    day_of_week=cron.get("day_of_week", "*"),
                    timezone="Asia/Ho_Chi_Minh"
                )

            elif job_type == "date":
                run_at_str = job.get("run_at")
                run_at_utc = parse_vn_time_to_utc(run_at_str)
                trigger = DateTrigger(run_date=run_at_utc)

            else:
                print(f"[SKIP] Unknown job type: {job_type}")
                continue

            scheduler.add_job(
                func=send_quans_to_kafka,
                trigger=trigger,
                id=job_id,
                name=job_name,
                kwargs=job_kwargs,
                replace_existing=True
            )

            print(f"[SCHEDULED] {job_name} ({job_type}) - id={job_id}")

        except Exception as e:
            print(f"[ERROR] Failed to schedule job '{job_name}' ({job_type}) - {e}")