# -*- coding: utf-8 -*-
from flask import Flask, request, jsonify
import json, os
from flask_cors import CORS

app = Flask(__name__)
CORS(app)

DATA_FILE = "users.json"

def load_data():
    if not os.path.exists(DATA_FILE):
        with open(DATA_FILE, "w") as f:
            json.dump({}, f)
    with open(DATA_FILE, "r") as f:
        return json.load(f)

def save_data(data):
    with open(DATA_FILE, "w") as f:
        json.dump(data, f, indent=4)

@app.route("/register", methods=["POST"])
def register():
    data = load_data()
    req = request.json

    username = req.get("username")
    email = req.get("email")
    password = req.get("password")

    if username in data:
        return jsonify({"success": False, "message": "Username already exists"})

    data[username] = {
        "email": email,
        "password": password,
        "progress": 1      
    }

    save_data(data)
    return jsonify({"success": True, "message": "User registered successfully"})

@app.route("/login", methods=["POST"])
def login():
    data = load_data()
    req = request.json

    username = req.get("username")
    password = req.get("password")

    if username not in data or data[username]["password"] != password:
        return jsonify({"success": False, "message": "Invalid login"})

    # --- «· ⁄œÌ· Â‰« ---
    #  „  ≈÷«›… "username": username ·ﬂÌ Ì ⁄—› ⁄·ÌÂ «·ÌÊ‰Ì Ì
    return jsonify({
        "success": True,
        "message": "Login successful",
        "progress": data[username]["progress"],
        "username": username 
    })
    # -------------------

@app.route("/save_progress", methods=["POST"])
def save_progress():
    print("SAVE PROGRESS CALLED")  # Debug

    data = load_data()
    req = request.json

    print("REQ:", req)  # Debug

    username = req.get("username")
    progress = req.get("progress")

    print("USERNAME:", username)
    print("PROGRESS:", progress)

    if username in data:
        data[username]["progress"] = progress
        save_data(data)
        print("SAVED:", data[username])  # Debug
        return jsonify({"success": True, "message": "Progress saved"})

    print("USER NOT FOUND!")  # Debug
    return jsonify({"success": False, "message": "User not found"})

@app.route("/load_progress", methods=["POST"])
def load_progress():
    data = load_data()
    req = request.json

    username = req.get("username")

    if username not in data:
        return jsonify({"success": False, "message": "User not found"})

    return jsonify({"success": True, "progress": data[username]["progress"]})

if __name__ == "__main__":
    app.run(host="0.0.0.0", port=int(os.environ.get("PORT", 5000)))