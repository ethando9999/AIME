# Environment
* OS: best on Ubuntu 22.04 LTS
    * The Azure Speech SDK does not support OpenSSL 3.0, which is the default in Ubuntu 22.04 so Using Google Synthesis or install the latest libssl1.1 either as a binary package
* Python version: 3.10.6 (python >= 3.8)

# Run step by step

## 1. Run RVC API INFERENCE 
* source: https://github.com/Thaterainc/AIME/tree/coreapi-vocode

Install ffmpeg for load_audio
```
sudo apt-get install ffmpeg
```

In window dowload lastest ffmpeg from https://github.com/BtbN/FFmpeg-Builds/releases and put ffmpeg.exe in folder rvcapi_inference

Install and run using setup.sh
```
chmod +x setup.sh
./setup.sh
```

*NOTE In MAC :

*if setup error while install requirements please update pip to the lastest version*

```
python3 -m pip install --upgrade pip
```

*if run error **"Torch not compiled with CUDA enabled"***

*please install cudatoolkit & pytorchcuda or run api with cpu:*
```
python3 api.py --cpu
```


Example pretrained model in character/male_test1
- characters/
  - male_test1/
    - model.pth
    - added_index.index

*Inference is using GPU it maybe need cudatoolkit, pytorchcuda*

*Using CPU is OK but slower than GPU 10x time - testing on google colab GPU T4 and CPU Xeon (R) 2.30Ghz* 



**Inference Server runing on http://127.0.0.1:50011/**

**Endpoint: http://127.0.0.1:50011/http_inference?f0_up_key=0&f0_method=harvest&index_rate=1&sr=44100&character_id=male_test1**

## 2. Run CORE API VOCODE
* source: https://github.com/Thaterainc/AIME/tree/***/coreapi

Create and activate enviroments
``` 
python3 -m venv venv
source ./venv/bin/activate
```

Install requirements

```
pip install -r requirements.txt
```



We need to set the following environment variables (or set them in .env file). Database is MySQL

```
OPENAI_API_KEY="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",
DEEPGRAM_API_KEY="85a559ba92007d708ab2d2b12c2f2e50f2c339fa",
AZURE_SPEECH_KEY="3a8647ab983d43999d523f1c960a3108",
AZURE_SPEECH_REGION="japanwest",
PINECONE_API_KEY="c010f7d4-d870-4264-ad4f-bd910733ea48",
PINECONE_ENVIRONMENT="us-east1-gcp"

DB_HOST=aimedb
DB_NAME=aime
DB_USER=root
DB_PASSWORD=root

LINE_CHANNEL_SECRET="b650e244f49b1d7f5762e1a79f5106ca"
LINE_CHANNEL_ACCESS_TOKEN="M09OJ9XmkXtgvOLyQszJNIjyoMx5+K7UqhX3LTHEzargrAbAxOfjLVWgK42j0FUufLJuPuppunWLPfbCOFShtEH96DMu117m/WMq0fDUgVtz7/Fb+07sA6d9q+mzkYYV9pQjFGVRuCETLJuGs4cgngdB04t89/1O/w1cDnyilFU="
LINE_CHANNEL_ACCESS_TOKEN_LOGIN="1660973742"
LINE_CHANNEL_SECRET_LOGIN="5391b54de31f22bfe9b966e1d1c57c4b"
```

Currently the pinecode index_name and namespace is hardcoded in run.py. We will take them from database

```
index_name = "characters"
namespace = "doctor"
```

Migration new tables

```
alembic upgrade head
```

Run

```
python3 run.py
```

**Server running on http://127.0.0.1:5000/**

## 3. Test using Vocode React App

Clone repo
```
git clone https://github.com/vocodedev/vocode-react-demo.git
```

Install

```
cd vocode-react-demo
npm install
```

Optional if install error:

```
npm audit fix
```
or

```
npm audit fix --force
```

Connect App vs Vocode API

**Edit file src/components/Conversation.tsx in line 19-21**
```
  const { status, start, stop, analyserNode } = useConversation({
    backendUrl: "ws://127.0.0.1:5000/conversation/male_test1",
    audioDeviceConfig,
  });

```

Start

```
npm start
```

**Server running on http://127.0.0.1:3000/**


## 4. Run RVC API for TRAINING

source: https://github.com/Thaterainc/AIME/tree/coreapi-vocode/rvcapi_train

*need pretrained model, G48k.pth, D48k.pth, hubert_base.pt (it automatic download when run setup.sh)*

Install and run using setup.sh
```
chmod +x setup.sh
./setup.sh
```

**Server running on http://127.0.0.1:50012/**

Put dataset_folder in rvcapi_train
- rvcapi_train/
  - dataset/
    - 1.wav
    - 2.wav
    - ...

*Training is using GPU it maybe need cudatoolkit, pytorchcuda*

*Using CPU is not available*

**Endpoint :http://127.0.0.1:50012/train?path_dataset=./dataset&character_id=modelname&batch_size=1&epochs=5&save_frequency=1**

## 5. Training using RVC WebUI

* source: https://colab.research.google.com/github/liujing04/Retrieval-based-Voice-Conversion-WebUI/blob/main/Retrieval_based_Voice_Conversion_WebUI.ipynb#scrollTo=Mwk7Q0Loqzjx

### a. Create a copy botebook and change setting
File -> Save a copy in drive. *It will create a copy in your Drive.*

Change the setting in "Runtime -> Change runtime type" -> uncheck *Omit code cell output when saving this notebook* -> Save

<img src="./images/setting_output.png"  width="30%" height="30%">

Run cells one by one

### b. Restart kernel

In 2rd cell, after install packages you must restart kernel to use new numpy version
<img src="./images/restart.png"  width="60%">

### c. Change path to zip dataset
Upload your dataset to Drive and change DATASET path

<img src="./images/path_dataset.png"  width="60%">

### d. Runing WebUI using Colab
It will create public link, click it to run WebUI

<img src="./images/public_link.png"  width="60%">

### e. Change configs

Move to train tab and change configs

- 1. name model
- 2. sample rate
- 3. sing or normal talk 
- 4. path dataset
- 5. specify speaker ID
- 6. extract feature algorithm
- 7. save frequency
- 8. epochs
- 9. batch size
- 10. only save lastest check point
- 11. save dataset into memory for fast training (using for dataset < 10mins)

<img src="./images/training_config.png"  width="100%">

### f. Training

Click one-click traning

Check training status and logs in colab cell

<img src="./images/log.png"  width="60%">

### g. Inference using our RVC API INFERENCE

Features and index save in /content/Retrieval-based-Voice-Conversion-WebUI/logs/mymodel

If you **can not see** .index, and .npy please check "path to dataset"

- logs/
  - mymodel/
    - added_IVF174_Flat_nprobe_4.index

Weights save in /content/Retrieval-based-Voice-Conversion-WebUI/weights/mymodel.pth

- weights/
  - mymodel.pth

**Download, rename and put them into rvcapi_inference/character/male_test1/**
- characters/
  - male_test1/
    - model.pth
    - added_index.index

# Build with Docker

Edit file docker-compose.yml:

## **Using Mac:**
```
  rvcapi:
    build: 
      context: ./rvcapi_inference
      dockerfile: Dockerfile.Mac
    command: --cpu
    ports:
      - "50011:50011"
```


```
docker-compose up --build
```

rvc api will use CPU for inference

## **Using Windown/Ubuntu:**

- No use GPU:

```
  rvcapi:
    build: 
      context: ./rvcapi_inference
      dockerfile: Dockerfile
    command: --cpu
    ports:
      - "50011:50011"
```
```
docker-compose up --build
```

- Use GPU:
```
  rvcapi:
    build: 
      context: ./rvcapi_inference
      dockerfile: Dockerfile

      deploy:
        resources:
          reservations:
            devices:
              - driver: nvidia
                count: 1
                capabilities: [gpu]
    ports:
      - "50011:50011"
```

```
docker-compose up --build
```