def log_action(action: str, status: str, detail: str = ""):
    colors = {
        "ON": "\033[92m",       # green
        "OFF": "\033[91m",      # red
        "RELOAD": "\033[96m",   # cyan
    }
    reset = "\033[0m"

    icons = {
        "ON": "🚀",
        "OFF": "🛑",
        "RELOAD": "🔁"
    }

    print(f"{colors.get(action, '')}[{action}] {icons.get(action,'')} {status} {detail}{reset}")
