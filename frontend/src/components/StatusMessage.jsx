function StatusMessage({ bericht, type = "info" }) {
    if (!bericht) {
        return null;
    }
 
    const isFout = type === "error";
 
    return (
        <p
            className={`status-message ${type}`}
            role={isFout ? "alert" : "status"}
        >
            {bericht}
        </p>
    );
}
 
export default StatusMessage;