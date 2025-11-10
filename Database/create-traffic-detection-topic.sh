TOPIC="traffic_detection"
PARTITIONS=4
REPLICATION=2
BOOTSTRAP_SERVER="localhost:9092" 

kafka-topics.sh --create \
  --if-not-exists \
  --bootstrap-server $BOOTSTRAP_SERVER \
  --replication-factor $REPLICATION \
  --partitions $PARTITIONS \
  --topic $TOPIC

kafka-configs.sh --alter \
  --bootstrap-server $BOOTSTRAP_SERVER \
  --entity-type topics \
  --entity-name $TOPIC \
  --add-config min.insync.replicas=1,\
retention.ms=43200000,\
max.message.bytes=2097152,\
retention.bytes=1073741824  # = 1 GB
