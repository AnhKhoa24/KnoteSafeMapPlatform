from kafka.admin import KafkaAdminClient, NewTopic, ConfigResource, ConfigResourceType
from kafka.errors import TopicAlreadyExistsError
import logging

# ==== CONFIG ====
KAFKA_BOOTSTRAP_SERVERS = ["localhost:29092", "localhost:29094"]
TOPIC_NAME = "traffic_detection"
PARTITIONS = 4
REPLICATION = 2

TOPIC_CONFIG = {
    "min.insync.replicas": "1",
    "retention.ms": "43200000",
    "max.message.bytes": "2097152",
    "retention.bytes": "1073741824"
}

# ==== CREATE TOPIC ====
def create_topic():
    admin = KafkaAdminClient(
        bootstrap_servers=KAFKA_BOOTSTRAP_SERVERS,
        client_id="topic_creator"
    )

    topic = NewTopic(
        name=TOPIC_NAME,
        num_partitions=PARTITIONS,
        replication_factor=REPLICATION,
        topic_configs=TOPIC_CONFIG
    )

    try:
        admin.create_topics([topic])
        print(f"✅ Topic '{TOPIC_NAME}' created.")
    except TopicAlreadyExistsError:
        print(f"⚠️ Topic '{TOPIC_NAME}' already exists. Updating config...")
        update_config(admin)

    admin.close()

# ==== UPDATE CONFIG IF TOPIC EXISTS ====
def update_config(admin):
    resource = ConfigResource(ConfigResourceType.TOPIC, TOPIC_NAME)

    # incremental config update
    config_entries = {key: value for key, value in TOPIC_CONFIG.items()}

    admin.incremental_alter_configs([
        (resource, [{"op": "SET", "name": key, "value": value} for key, value in config_entries.items()])
    ])

    print(f"✅ Updated config for topic '{TOPIC_NAME}'.")

if __name__ == "__main__":
    logging.basicConfig(level=logging.INFO)
    create_topic()
