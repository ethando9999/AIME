# Start with new Agent

## Prerequisite

### Database

- Prepare data of agent in database

![Agent](/images/agent_db.png)

![Dialogs](/images/dialogs_db.png)

### Prepare agent voice model

Follow the tutorial at https://github.com/Thaterainc/AIME/blob/develop/README.MD to train new agent voice

Put voice model files in `/rvcapi_inference/charaters/{agentID}`

![Agent model file](/images/character_model_file.png)

### Start conversation

Run coreapi and rvcapi_inference server

```
docker-compose up --build
```

Use https://github.com/vocodedev/vocode-react-demo to test conversation with agent 

Change `backend url` in `src/components/Conversation.tsx` like this `ws://127.0.0.1:5000/conversation/{agentID}`, in my case that is the agentID of `mari`

![Backend URL](/images/fe_backendurl.png)

Start conversation and you can talk with the agent:

![Conversation](/images/conversation.png)




