from Utils.sendMessge import send_quans_to_kafka

def scheduled_job():
    try:
        count = send_quans_to_kafka()
        print(f"[SUCCESS] Successfully sent {count} messages to Kafka.")
    except Exception as e:
        print(f"[ERROR] Error sending message: {e}")

def setup_scheduler(scheduler, minutes: int):
    scheduler.remove_all_jobs()
    scheduler.add_job(scheduled_job, "interval", minutes=minutes)
    print(f"[ON] Scheduler resets every {minutes} minutes.")
