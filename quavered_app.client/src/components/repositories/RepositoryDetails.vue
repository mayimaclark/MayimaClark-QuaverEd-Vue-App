<template>
  <div class="details">
    <button
      class="close-btn float-end"
      aria-label="Close"
      type="button"
      @click="viewTable()">
      <span>&times;</span>
    </button>
    <div class="details-container mt-4">
      <div class="details-header d-flex flex-column">
        <span>Repository Details:</span>
      </div>
      <div class="repository-details d-flex flex-column mx-4 mb-2">
        <span>Repository ID: {{ selected?.id }}</span>
        <span>Name: {{ selected?.name }}</span>
        <span>Description: {{ selected?.description }}</span>
        <span>Owner Username: {{ selected?.owner.login }}</span>
        <span>Created Date: {{ selected?.createdDate }}</span>
        <span>Last Push Date: {{ selected?.lastPushDate }}</span>
        <span>Number of Stars: {{ selected?.stargazersCount }}</span>
        <div class="d-flex">
          <span>URL:
            <a :href="selected?.htmlUrl">{{ selected?.htmlUrl }}</a>
          </span>
        </div>
      </div>
    </div>
  </div>
</template>
<script lang="js">
  import { defineComponent } from 'vue';
  export default defineComponent({
    props: {
      selected: Object
    },
    methods: {
      //bubble up event to reset the selected repo and close the detail view
      viewTable () {
        this.$emit("update-view-details-open", false);
        this.$emit("update-selected", null);
      }
    }
  });
</script>
<style lang="scss" scoped>
.details-container {
  width: 525px;
  height: 290px;
  padding: 20px;
  border: 1px solid black;
  border-radius: 15px;
}
</style>
