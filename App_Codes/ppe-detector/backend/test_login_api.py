import requests
import json
import logging

logging.basicConfig(level=logging.INFO)

try:
    logging.info("Sending login request...")
    res = requests.post(
        "http://localhost:8080/auth/login",
        json={"username": "superadmin", "password": "admin123"},
        timeout=10
    )
    logging.info(f"Response Status: {res.status_code}")
    logging.info(f"Response Body: {res.text}")
except Exception as e:
    logging.error(f"Request failed: {e}")
