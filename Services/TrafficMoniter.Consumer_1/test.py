from Utils.callgRPC import send_notification

if __name__ == "__main__":
    res = send_notification(
        group_code="quan_2",
        title="Đơn hàng mới",
        content="Đơn hàng #A145 đang chờ xử lý"
    )
    print("Result:", res.message)
