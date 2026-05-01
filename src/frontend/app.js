const apiBaseUrl = "http://localhost:5215";

const keycloak = new Keycloak({
  url: "http://localhost:8081",
  realm: "sso-fcm-demo",
  clientId: "sso-fcm-demo-api"
});

const elements = {
  authState: document.querySelector("#authState"),
  loginButton: document.querySelector("#loginButton"),
  logoutButton: document.querySelector("#logoutButton"),
  userName: document.querySelector("#userName"),
  tokenState: document.querySelector("#tokenState"),
  profileButton: document.querySelector("#profileButton"),
  registerDeviceButton: document.querySelector("#registerDeviceButton"),
  sendNotificationButton: document.querySelector("#sendNotificationButton"),
  profileOutput: document.querySelector("#profileOutput"),
  deviceOutput: document.querySelector("#deviceOutput"),
  notificationOutput: document.querySelector("#notificationOutput"),
  deviceToken: document.querySelector("#deviceToken"),
  platform: document.querySelector("#platform"),
  title: document.querySelector("#title"),
  body: document.querySelector("#body")
};

elements.loginButton.addEventListener("click", () => {
  keycloak.login({ redirectUri: window.location.origin });
});

elements.logoutButton.addEventListener("click", () => {
  keycloak.logout({ redirectUri: window.location.origin });
});

elements.profileButton.addEventListener("click", loadProfile);
elements.registerDeviceButton.addEventListener("click", registerDeviceToken);
elements.sendNotificationButton.addEventListener("click", sendNotification);

try {
  const authenticated = await keycloak.init({
    onLoad: "check-sso",
    pkceMethod: "S256",
    checkLoginIframe: false
  });

  renderAuthState(authenticated);
} catch (error) {
  renderError(elements.profileOutput, "Could not initialize Keycloak.", error);
}

function renderAuthState(authenticated) {
  elements.authState.textContent = authenticated ? "Signed in" : "Signed out";
  elements.loginButton.disabled = authenticated;
  elements.logoutButton.disabled = !authenticated;
  elements.profileButton.disabled = !authenticated;
  elements.registerDeviceButton.disabled = !authenticated;
  elements.sendNotificationButton.disabled = !authenticated;
  elements.userName.textContent = authenticated
    ? keycloak.tokenParsed?.preferred_username ?? keycloak.tokenParsed?.sub ?? "Authenticated user"
    : "Not signed in";
  elements.tokenState.textContent = authenticated ? "Available" : "Not available";
}

async function loadProfile() {
  await callApi({
    output: elements.profileOutput,
    method: "GET",
    path: "/api/profile/me"
  });
}

async function registerDeviceToken() {
  await callApi({
    output: elements.deviceOutput,
    method: "POST",
    path: "/api/devices/register-token",
    body: {
      deviceToken: elements.deviceToken.value,
      platform: elements.platform.value
    },
    emptySuccessMessage: "Device token registered successfully."
  });
}

async function sendNotification() {
  await callApi({
    output: elements.notificationOutput,
    method: "POST",
    path: "/api/notifications/send",
    body: {
      title: elements.title.value,
      body: elements.body.value,
      userId: null
    }
  });
}

async function callApi({ output, method, path, body, emptySuccessMessage }) {
  output.textContent = "Calling API...";

  try {
    await keycloak.updateToken(30);

    const response = await fetch(`${apiBaseUrl}${path}`, {
      method,
      headers: {
        Authorization: `Bearer ${keycloak.token}`,
        ...(body ? { "Content-Type": "application/json" } : {})
      },
      body: body ? JSON.stringify(body) : undefined
    });

    const contentType = response.headers.get("content-type") ?? "";
    const payload = contentType.includes("application/json")
      ? await response.json()
      : await response.text();

    if (!response.ok) {
      output.textContent = JSON.stringify({
        status: response.status,
        error: payload
      }, null, 2);
      return;
    }

    output.textContent = payload
      ? JSON.stringify(payload, null, 2)
      : emptySuccessMessage ?? `Success: ${response.status}`;
  } catch (error) {
    renderError(output, "API call failed.", error);
  }
}

function renderError(output, message, error) {
  output.textContent = JSON.stringify({
    message,
    detail: error instanceof Error ? error.message : String(error)
  }, null, 2);
}
