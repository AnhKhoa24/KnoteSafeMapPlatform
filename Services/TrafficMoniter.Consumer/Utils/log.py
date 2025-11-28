def LogHeaderMSG(id: str, msg: any):
   print("\n\n")
   print("="*80)
   print(f"A new message with Id: {id} ")
   print(f"[CONSUMER] Partition={msg.partition}, Offset={msg.offset}, Key={msg.key}")